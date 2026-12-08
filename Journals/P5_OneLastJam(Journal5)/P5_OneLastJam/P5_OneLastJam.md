
Outlined Steps 
1. Maze creation 
2. Material implementation
3. Flashlight implementation (now ditched)
4. UI menus 
5. Orb pickup + randomly generated on the map (sound that gets louder as the player gets closer to it)
6. Enemy UI (probably a pair of eyes or a wall of black)
7. Enemy code + sound (sound gets louder as it approaches the user & gets faster as the user picks up more orbs (if have time)) 
8. Screen shake addition + sound 
9. Map UI when user has picked up all orbs (door opens) 
10. End menu UI + code when exiting door 
11. Atmospheric sound 


Tutorials consulted: 
Maze tutorial
https://www.youtube.com/watch?v=TMOEYdV4Ot4 
Flashlight tutorial
https://www.youtube.com/watch?v=SKZBJeheNRg
Main menu tutorials 
https://www.youtube.com/watch?v=pcyiub1hz20 

AI Usage: for bugfixes, identifying specific lines of code to change & learning what code did to be implemented 


-> Maze Creation 
I knew right from the beginning that I wanted to make a procedurally generated maze style game. I didn't want to manually create my own level and I also wanted to see what it took to make a maze like that. 
The maze creation was a very rewarding first part of the game that came together, as it set the skeleton and base of what I wanted to make. 
- Following the tutorial above, I had to create a prefab of a cell, which encompassed a 'ceiling',  'floor' alongside four 'walls' to create something such like this below: ![[Pasted image 20261207181810.png|576]]
- From there, using the code that was provided in the tutorial, an algorithm was created in order to duplicate said cell prefab a number of times. During each duplication, a check was done for each of the walls of the cell; which either removed a wall if I was touching another wall of another cell in an inappropriate manner or kept the wall as it was. Testing my code out for the first time, the maze was created, however there was a log of bugs to go over. For example, it could have been that I did not copy the code properly so it produced a different result. 
  So the initial maze looked like this after the first run-time, the walls interlinking all the time and in general, just really messy:
  ![[Pasted image 20261207183225.png|622]]
  ![[Pasted image 20261207183624.png|623]]
- After cross referencing my own code and the tutorial's to no avail, I decided to ask AI because it could potentially get too tedious or there was probably a couple of lines that I missed. This was the case, and it ended up becoming a more concrete looking maze which I was very happy with how it turned out. 
- More problems arose however when it was time to assign materials to the cell prefab. Due to the material I chose, I did not want to change it to a shader of type Universal Render Pipeline, meaning I wanted to keep the texture that I wanted from the material I chose. Because the material itself is dynamic in nature, it sticks out, and created a lot of small gaps in between each of the walls of the cell prefab like this: 
  ![[Pasted image 20261207184630.png|623]]
- This was really tedious because I had to fiddle with a lot of the settings in the materials, which included either removing certain aspects of the material, increasing or decreasing the height displacement dial (which ended up being the solution) and the max tessellation dial. Through a lot of trial and error, I finally achieved the resulted closest to what I wanted, however I did realize after finishing everything that there was still very very faint gaps if one looked close enough. Aside from that it was seamless. 
- Another bug that came up for some reason was the material shifting; see shown below. For this I had to consult AI because it ended up being a very specific setting that was not material related. ![[67DB44A3-46CB-4305-8A61-02E3738E8EDE (1).mov]]
-> Flashlight 
- Initially, I wanted to implement a flashlight simply because I wanted to understand how it worked and I sort of geek whenever an element starts working in my game. So I implemented it using the tutorial provided, however I do see how it became a useless mechanic afterwards, as I didn't really use it for anything in the future. So I just left it as is, keeping the flashlight constant. 

-> UI Menu 
- This was a short and easy step, used a short tutorial and implemented it to my own game aesthetics. For the background I made it myself in Photoshop using an image of a type of wood and applied multiple filters on it. 

-> Orb Pickup & UI
- This was pretty simple to do, as I just reused code from my previous prototype (which included the code for pickup up the orbs and the counter UI as well). 
- Once that was done, I had to make sure that each orb spawned a certain distance away from each other. Which gave the following result: 
  ![[Pasted image 20261208015150.png]]
- Since the maze was different every time, the orbs would be in slightly different spots every time as well, but they would tend to keep the same relative spots on the outer points of the maze. 
- If I were to change this in the future it would be so that the positions of the spawned orbs would be more random and sparatic. 
- I then added a glowing material to them as well as changed the sound for when they were picked up. 

-> 
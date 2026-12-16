# ICGExam

Hologram Shader (fireball)
I used a modified version of the hologram shader to recreate a fireball. I added multiple colours, a base colour , rim colour, and a colour blending the two. I also added a noise multiplier so its not just a plain sphere
<img width="1275" height="577" alt="image" src="https://github.com/user-attachments/assets/6b380c46-9fd2-4333-9a72-71ac883a6367" />


Water Shader
I used a scrolling noise texture to shift the colours of the water and also displace the vectors to create waves. I used Unity's built in plane so there aren't enough vectors to see much of a noticable differrence in the height.
<img width="1318" height="542" alt="image" src="https://github.com/user-attachments/assets/b31c2694-dd6a-4f41-b895-3a09f3111f22" />


Tint Shader (Player)
I modified the texture tint shader to allow different parts to be coloured differently. It has a main texture and a colour texture. The idea is that the colour texture would contain a map that allows the colour customization of 4 different parts. Each part should set the value of one channel (rgba) to 1 and the rest to 0. Depending on which channel is set to 1, the chosen colour for that area will be multipled to the main texture.
<img width="1087" height="581" alt="image" src="https://github.com/user-attachments/assets/779cb191-aa38-409e-a667-4188ac6747cc" />
<img width="915" height="572" alt="image" src="https://github.com/user-attachments/assets/8b44da05-b3b2-4b89-aeb9-1958b0a0911a" />


Transparency Shader (Slash)
I used the uv of a warped plane to create the curve of the slash. By using the uv's x, i blended between the base and edge colour. I used a stretched noise texture to make it less flat and used the uv's y along with a float the object updates to create the animated effect. 
<img width="1042" height="591" alt="image" src="https://github.com/user-attachments/assets/63135a97-93c6-4cb8-b82a-a0e74dea4b13" />

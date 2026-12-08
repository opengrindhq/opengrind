A straight road has robots and repair factories standing at different positions on it. `robot[i]` is the position of robot `i`. `factory[j]` is `[position_j, limit_j]`: factory `j` stands at `position_j` and can repair at most `limit_j` robots.

Every robot starts broken and walks along the road at the same speed, in whichever direction you choose for it. A robot is repaired by the first factory it reaches that still has room. From then on it stays where it is. A factory with no room left is simply walked past.

Return the least total distance the robots walk, added together over all of them. Every robot can be repaired.

## Constraints

- `1 <= robot.length, factory.length <= 100`
- `factory[j].length == 2`
- `-10^9 <= robot[i], position_j <= 10^9`
- `0 <= limit_j <= robot.length`
- Robot positions are distinct, and factory positions are distinct. A robot may start on a factory's position.
- The input always lets every robot be repaired.

Broken robots and repair factories stand along a straight road. `robot[i]` is the position of robot `i`. `factory[j]` is `[position_j, limit_j]`: factory `j` stands at `position_j` and can repair at most `limit_j` robots.

<figure data-figure="question"></figure>

You choose which way each robot walks, left or right. A robot is repaired by the first factory it reaches that still has room, and it stops there. It walks straight past a factory with no room left.

Return the least total distance the robots walk, added together over all of them.

## Constraints

- `1 <= robot.length, factory.length <= 100`
- `factory[j].length == 2`
- `-10^9 <= robot[i], position_j <= 10^9`
- `0 <= limit_j <= robot.length`
- Robot positions are distinct, and factory positions are distinct. A robot may start on a factory's position.
- Neither list has to be in order of position.
- The input always lets every robot be repaired.

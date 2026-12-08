class Solution {
public:
    void cleanRoom(Robot& robot) {
        set<pair<int, int>> seen;
        visit(robot, seen, 0, 0, 0);
    }

private:
    void goBack(Robot& robot) {
        robot.turnRight();
        robot.turnRight();
        robot.move();
        robot.turnRight();
        robot.turnRight();
    }
    void visit(Robot& robot, set<pair<int, int>>& seen, int row, int col, int facing) {
        static const int steps[4][2] = {{-1, 0}, {0, 1}, {1, 0}, {0, -1}};
        seen.insert({row, col});
        robot.clean();
        for (int i = 0; i < 4; i++) {
            int d = (facing + i) % 4;
            int r = row + steps[d][0], c = col + steps[d][1];
            if (!seen.count({r, c}) && robot.move()) {
                visit(robot, seen, r, c, d);
                goBack(robot);
            }
            robot.turnRight();
        }
    }
};

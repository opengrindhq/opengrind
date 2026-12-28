#include <string>
#include <vector>
using namespace std;

class Robot {
    int right, top, loop;
    int corner1, corner2, corner3;  // the step count at three of the corners, in walking order
    int s = 0;  // steps taken around the border; 0 is the start cell
    bool moved = false;

    // The cell and facing direction after s steps around the border.
    void locate(int& x, int& y, string& facing) const {
        if (s == 0) {
            x = 0; y = 0;
            facing = moved ? "South" : "East";
        } else if (s <= corner1) {
            x = s; y = 0;
            facing = "East";
        } else if (s <= corner2) {
            int past = s - corner1;
            x = right; y = past;
            facing = "North";
        } else if (s <= corner3) {
            int past = s - corner2;
            x = right - past; y = top;
            facing = "West";
        } else {
            int past = s - corner3;
            x = 0; y = top - past;
            facing = "South";
        }
    }

public:
    Robot(int width, int height) {
        right = width - 1;
        top = height - 1;
        loop = 2 * (width + height) - 4;  // the number of border cells
        corner1 = right;
        corner2 = corner1 + top;
        corner3 = corner2 + right;
    }

    void step(int num) {
        int total = s + num;
        s = total % loop;
        moved = true;
    }

    vector<int> getPos() const {
        int x = 0, y = 0;
        string facing;
        locate(x, y, facing);
        return {x, y};
    }

    string getDir() const {
        int x = 0, y = 0;
        string facing;
        locate(x, y, facing);
        return facing;
    }
};

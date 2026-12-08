#include <string>
#include <vector>
using namespace std;

class Robot {
    int w, h, loop;
    int s = 0;  // steps taken around the border; 0 is the start cell
    bool moved = false;

    // The cell and facing direction after s steps around the border.
    void locate(int& x, int& y, string& dir) const {
        if (s == 0) {
            x = 0; y = 0;
            dir = moved ? "South" : "East";
        } else if (s <= w - 1) {
            x = s; y = 0;
            dir = "East";
        } else if (s <= w + h - 2) {
            x = w - 1; y = s - (w - 1);
            dir = "North";
        } else if (s <= 2 * w + h - 3) {
            x = w - 1 - (s - (w + h - 2)); y = h - 1;
            dir = "West";
        } else {
            x = 0; y = h - 1 - (s - (2 * w + h - 3));
            dir = "South";
        }
    }

public:
    Robot(int width, int height) : w(width), h(height), loop(2 * (width + height) - 4) {}

    void step(int num) {
        s = (s + num) % loop;
        moved = true;
    }

    vector<int> getPos() const {
        int x = 0, y = 0;
        string dir;
        locate(x, y, dir);
        return {x, y};
    }

    string getDir() const {
        int x = 0, y = 0;
        string dir;
        locate(x, y, dir);
        return dir;
    }
};

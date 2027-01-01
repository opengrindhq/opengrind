#include <vector>
using namespace std;

class Solution {
public:
    vector<int> countSurvivors(vector<int>& asteroids, vector<int>& lefts, vector<int>& rights) {
        vector<int> out;
        for (size_t k = 0; k < lefts.size(); k++) {
            int l = lefts[k], r = rights[k];
            vector<int> seg(asteroids.begin() + l, asteroids.begin() + r + 1);
            while (true) {
                vector<int> before = seg;
                vector<int> lost;  // positions destroyed in this pass, the right one first
                for (int i = 0; i + 1 < (int)before.size(); i++) {
                    if (before[i] > 0 && before[i + 1] < 0) {
                        int a = before[i], b = -before[i + 1];
                        if (a >= b) lost.push_back(i + 1);
                        if (a <= b) lost.push_back(i);
                        break;
                    }
                }
                if (lost.empty()) break;
                for (int j : lost) seg.erase(seg.begin() + j);
            }
            out.push_back((int)seg.size());
        }
        return out;
    }
};

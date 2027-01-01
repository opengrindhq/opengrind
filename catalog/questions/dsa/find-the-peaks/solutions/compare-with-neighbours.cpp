#include <vector>
using namespace std;

class Solution {
public:
    vector<int> findPeaks(vector<int>& mountain) {
        vector<int> peaks;
        for (int i = 1; i + 1 < (int)mountain.size(); i++) {  // the two ends never count
            int before = mountain[i - 1], value = mountain[i], after = mountain[i + 1];
            if (value > before && value > after) {
                peaks.push_back(i);
            }
        }
        return peaks;
    }
};

#include <vector>
using namespace std;

class Solution {
public:
    vector<int> findPeaks(vector<int>& mountain) {
        // First pass: keep the positions taller than the one before.
        vector<int> rises;
        for (int i = 1; i + 1 < (int)mountain.size(); i++) {
            int before = mountain[i - 1], value = mountain[i];
            if (value > before) {
                rises.push_back(i);
            }
        }
        // Second pass: of those, keep the ones taller than the one after.
        vector<int> peaks;
        for (int kept : rises) {
            int height = mountain[kept], after = mountain[kept + 1];
            if (height > after) {
                peaks.push_back(kept);
            }
        }
        return peaks;
    }
};

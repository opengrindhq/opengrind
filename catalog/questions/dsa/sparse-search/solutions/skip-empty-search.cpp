#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int sparseSearch(vector<string>& words, string target) {
        int lo = 0, hi = (int)words.size() - 1;
        while (lo <= hi) {
            int mid = lo + (hi - lo) / 2;
            int near = mid;
            // Step back to the nearest word, but never past lo.
            while (near >= lo && words[near].empty()) near--;
            if (near < lo) {
                lo = mid + 1;  // no word between lo and mid
                continue;
            }
            const string& word = words[near];
            if (word == target) return near;
            if (word < target) lo = mid + 1;
            else hi = near - 1;
        }
        return -1;
    }
};

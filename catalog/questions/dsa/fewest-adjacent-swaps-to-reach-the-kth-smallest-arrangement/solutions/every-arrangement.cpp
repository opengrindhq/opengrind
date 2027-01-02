#include <algorithm>
#include <set>
#include <string>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    int getMinSwaps(string num, int k) {
        // Make every arrangement once: put each digit into every gap of the shorter ones.
        set<string> made = {""};
        for (char digit : num) {
            set<string> grown;
            for (const string& part : made) {
                for (size_t p = 0; p <= part.size(); p++) {
                    grown.insert(part.substr(0, p) + digit + part.substr(p));
                }
            }
            made = move(grown);
        }

        // The kth one that is larger than num. A set keeps its items in order.
        string target;
        int count = 0;
        for (const string& candidate : made) {
            if (candidate > num) count++;
            if (count == k) {
                target = candidate;
                break;
            }
        }

        // Everything one swap away, then two swaps away, until the target turns up.
        vector<vector<string>> layers = {{num}};
        set<string> seen = {num};
        int swaps = 0;
        while (find(layers[swaps].begin(), layers[swaps].end(), target) == layers[swaps].end()) {
            vector<string> reached;
            for (const string& arrangement : layers[swaps]) {
                for (size_t p = 0; p + 1 < num.size(); p++) {
                    string swapped = arrangement;
                    swap(swapped[p], swapped[p + 1]);
                    if (seen.insert(swapped).second) reached.push_back(swapped);
                }
            }
            layers.push_back(reached);
            swaps++;
        }
        return swaps;
    }
};

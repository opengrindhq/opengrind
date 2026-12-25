#include <string>
#include <unordered_set>
#include <vector>
using namespace std;

class Solution {
public:
    long long distinctNames(vector<string>& ideas) {
        // Try every ordered pair and check both swapped words against the list.
        unordered_set<string> names(ideas.begin(), ideas.end());
        long long count = 0;
        for (int i = 0; i < (int)ideas.size(); i++) {
            for (int j = 0; j < (int)ideas.size(); j++) {
                if (i == j) {
                    continue;
                }
                const string& a = ideas[i];
                const string& b = ideas[j];
                string swappedA = b[0] + a.substr(1);
                string swappedB = a[0] + b.substr(1);
                if (!names.count(swappedA) && !names.count(swappedB)) {
                    count++;
                }
            }
        }
        return count;
    }
};

#include <unordered_set>
#include <vector>
using namespace std;

class Solution {
public:
    int subarrayBitwiseOrs(vector<int>& arr) {
        unordered_set<int> everything;
        // The distinct ORs of the runs that end at the current position.
        unordered_set<int> endingHere;
        for (int x : arr) {
            vector<int> candidates;
            for (int y : endingHere) candidates.push_back(y | x);  // every earlier run, longer by x
            candidates.push_back(x);                               // and x as a run of its own
            endingHere = unordered_set<int>(candidates.begin(), candidates.end());
            everything.insert(endingHere.begin(), endingHere.end());
        }
        return static_cast<int>(everything.size());
    }
};

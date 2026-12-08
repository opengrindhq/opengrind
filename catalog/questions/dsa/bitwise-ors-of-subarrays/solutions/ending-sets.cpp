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
            unordered_set<int> next;
            next.insert(x);
            for (int y : endingHere) next.insert(y | x);
            endingHere = next;
            everything.insert(endingHere.begin(), endingHere.end());
        }
        return static_cast<int>(everything.size());
    }
};

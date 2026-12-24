#include <unordered_map>
#include <unordered_set>
#include <vector>
using namespace std;

class Solution {
public:
    bool uniqueOccurrences(vector<int>& arr) {
        unordered_map<int, int> counts;
        for (int value : arr) {
            int count = counts[value] + 1;
            counts[value] = count;
        }
        unordered_set<int> distinct;
        for (auto& [value, tally] : counts) {
            distinct.insert(tally);  // a set keeps one copy, so an equal count adds nothing
        }
        return distinct.size() == counts.size();
    }
};

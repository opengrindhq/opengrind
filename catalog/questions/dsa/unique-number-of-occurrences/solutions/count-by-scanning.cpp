#include <algorithm>
#include <unordered_set>
#include <vector>
using namespace std;

class Solution {
public:
    bool uniqueOccurrences(vector<int>& arr) {
        unordered_set<int> distinct(arr.begin(), arr.end());
        vector<int> counts;
        for (int value : distinct) {
            int count = std::count(arr.begin(), arr.end(), value);  // reads the whole list
            counts.push_back(count);
        }
        return unordered_set<int>(counts.begin(), counts.end()).size() == counts.size();
    }
};

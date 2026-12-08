#include <algorithm>
#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> arrayRankTransform(vector<int>& arr) {
        vector<int> sorted = arr;
        sort(sorted.begin(), sorted.end());
        unordered_map<int, int> ranks;
        for (int value : sorted) {
            if (!ranks.count(value)) {
                int next = (int)ranks.size() + 1;
                ranks[value] = next;
            }
        }
        vector<int> result;
        for (int value : arr) result.push_back(ranks[value]);
        return result;
    }
};

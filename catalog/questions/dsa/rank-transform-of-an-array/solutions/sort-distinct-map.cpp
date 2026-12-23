#include <algorithm>
#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> arrayRankTransform(vector<int>& arr) {
        vector<int> ordered = arr;
        sort(ordered.begin(), ordered.end());
        unordered_map<int, int> ranks;
        for (int value : ordered) {
            if (!ranks.count(value)) {  // a repeat already has its rank
                int numbered = (int)ranks.size();  // exactly the values smaller than this one
                int rank = 1 + numbered;
                ranks[value] = rank;
            }
        }
        vector<int> result;
        for (int number : arr) {
            result.push_back(ranks[number]);
        }
        return result;
    }
};

#include <unordered_set>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> arrayRankTransform(vector<int>& arr) {
        vector<int> result;
        for (int value : arr) {
            unordered_set<int> below;  // the distinct values smaller than this one
            for (int other : arr) {
                if (other < value) below.insert(other);
            }
            int rank = 1 + (int)below.size();
            result.push_back(rank);
        }
        return result;
    }
};

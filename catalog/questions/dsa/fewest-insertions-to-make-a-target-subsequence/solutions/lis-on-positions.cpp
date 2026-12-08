#include <algorithm>
#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    int fewestInsertions(vector<int>& target, vector<int>& arr) {
        unordered_map<int, int> position;
        for (int i = 0; i < (int)target.size(); i++) position[target[i]] = i;
        vector<int> tails;
        for (int value : arr) {
            auto it = position.find(value);
            if (it == position.end()) continue;
            int p = it->second;
            auto spot = lower_bound(tails.begin(), tails.end(), p);
            if (spot == tails.end()) tails.push_back(p);
            else *spot = p;
        }
        return (int)target.size() - (int)tails.size();
    }
};

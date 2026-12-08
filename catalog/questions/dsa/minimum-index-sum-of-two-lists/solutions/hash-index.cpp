#include <climits>
#include <string>
#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    vector<string> findRestaurant(vector<string>& list1, vector<string>& list2) {
        unordered_map<string, int> position;
        for (int i = 0; i < (int)list1.size(); i++) position[list1[i]] = i;
        int best = INT_MAX;
        vector<string> result;
        for (int j = 0; j < (int)list2.size(); j++) {
            auto found = position.find(list2[j]);
            if (found == position.end()) continue;
            int total = found->second + j;
            if (total < best) {
                best = total;
                result.clear();
                result.push_back(list2[j]);
            } else if (total == best) {
                result.push_back(list2[j]);
            }
        }
        return result;
    }
};

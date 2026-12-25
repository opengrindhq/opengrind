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
            const string& name = list2[j];
            auto found = position.find(name);
            int i = found == position.end() ? -1 : found->second;
            if (i < 0) continue;
            int total = i + j;
            if (total < best) {
                best = total;
                result = {name};
            } else if (total == best) {
                result.push_back(name);
            }
        }
        return result;
    }
};

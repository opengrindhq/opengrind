#include <climits>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<string> findRestaurant(vector<string>& list1, vector<string>& list2) {
        int best = INT_MAX;
        vector<string> result;
        for (int i = 0; i < (int)list1.size(); i++) {
            const string& first = list1[i];
            for (int j = 0; j < (int)list2.size(); j++) {
                const string& second = list2[j];
                if (first != second) continue;
                int total = i + j;
                if (total < best) {
                    best = total;
                    result = {first};
                } else if (total == best) {
                    result.push_back(first);
                }
            }
        }
        return result;
    }
};

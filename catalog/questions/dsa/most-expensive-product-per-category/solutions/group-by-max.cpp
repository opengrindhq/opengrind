#include <string>
#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    vector<vector<string>> mostExpensivePerCategory(vector<string>& categories, vector<string>& names, vector<int>& prices) {
        unordered_map<string, int> best;
        vector<string> order;
        for (int i = 0; i < (int)categories.size(); i++) {
            auto it = best.find(categories[i]);
            if (it == best.end()) {
                best[categories[i]] = i;
                order.push_back(categories[i]);
            } else if (prices[i] > prices[it->second]) {
                it->second = i;
            }
        }
        vector<vector<string>> out;
        for (const string& c : order) {
            int i = best[c];
            out.push_back({c, names[i], to_string(prices[i])});
        }
        return out;
    }
};

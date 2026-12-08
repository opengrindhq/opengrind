#include <string>
#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    vector<bool> fulfillRequests(vector<string>& items, vector<int>& counts, vector<string>& requests) {
        unordered_map<string, int> stock;
        for (size_t i = 0; i < items.size(); i++) {
            stock[items[i]] = counts[i];
        }
        vector<bool> result;
        for (const string& name : requests) {
            auto it = stock.find(name);
            if (it != stock.end() && it->second > 0) {
                it->second--;
                result.push_back(true);
            } else {
                result.push_back(false);
            }
        }
        return result;
    }
};

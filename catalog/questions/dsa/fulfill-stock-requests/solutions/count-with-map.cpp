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
            int left = it == stock.end() ? 0 : it->second;
            if (left > 0) {
                it->second = left - 1;
                result.push_back(true);
            } else {
                result.push_back(false);
            }
        }
        return result;
    }
};

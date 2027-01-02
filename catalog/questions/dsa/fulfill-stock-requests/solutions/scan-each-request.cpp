#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<bool> fulfillRequests(vector<string>& items, vector<int>& counts, vector<string>& requests) {
        vector<int> stock = counts;
        vector<bool> result;
        for (const string& name : requests) {
            bool found = false;
            for (size_t i = 0; i < items.size(); i++) {
                if (items[i] == name && stock[i] > 0) {
                    stock[i]--;
                    found = true;
                    break;
                }
            }
            result.push_back(found);
        }
        return result;
    }
};

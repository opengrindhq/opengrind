#include <string>
#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    int menuBillingTotal(vector<string>& codes, vector<string>& names, vector<int>& prices, vector<string>& order) {
        unordered_map<string, int> priceOf;
        for (size_t i = 0; i < codes.size(); i++) priceOf[codes[i]] = prices[i];
        int total = 0;
        for (const string& code : order) total += priceOf[code];
        if (total < 300) total += 50;
        return total;
    }
};

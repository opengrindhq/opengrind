#include <algorithm>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<vector<string>> suggestedProducts(vector<string>& products, string searchWord) {
        sort(products.begin(), products.end());
        vector<vector<string>> answer;
        string prefix;
        for (char ch : searchWord) {
            prefix += ch;
            vector<string> found;
            auto it = lower_bound(products.begin(), products.end(), prefix);
            for (; it != products.end() && found.size() < 3 && it->compare(0, prefix.size(), prefix) == 0; ++it) {
                found.push_back(*it);
            }
            answer.push_back(found);
        }
        return answer;
    }
};

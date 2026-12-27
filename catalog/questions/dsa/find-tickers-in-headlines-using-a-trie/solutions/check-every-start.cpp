#include <set>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<string> findTickers(vector<string>& companies, vector<string>& tickers, string headline) {
        set<string> found;
        for (size_t k = 0; k < companies.size(); k++) {
            const string& name = companies[k];
            for (size_t i = 0; i + name.size() <= headline.size(); i++) {
                size_t matched = 0;
                for (char ch : name) {
                    char seen = headline[i + matched];
                    if (seen != ch) break;
                    matched++;
                }
                if (matched == name.size()) {
                    found.insert(tickers[k]);
                    break;
                }
            }
        }
        return vector<string>(found.begin(), found.end());
    }
};

#include <set>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<long long> auditIds(vector<long long>& ids) {
        long long verified = 1, total = 0;
        set<char> previous;
        for (size_t i = 0; i < ids.size(); i++) {
            total += ids[i];
            string text = to_string(ids[i]);
            set<char> digits(text.begin(), text.end());
            if (i > 0) {
                bool shared = false;
                for (char c : digits) {
                    if (previous.count(c)) shared = true;
                }
                if (!shared) verified = 0;
            }
            previous = digits;
        }
        return {verified, total};
    }
};

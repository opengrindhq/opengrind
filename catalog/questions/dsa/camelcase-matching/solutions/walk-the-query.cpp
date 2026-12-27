#include <cctype>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<bool> camelMatch(vector<string>& queries, string pattern) {
        vector<bool> answer;
        for (const string& query : queries) {
            // j: how many pattern letters are found, so pattern[j] is the letter needed next.
            size_t j = 0;
            bool ok = true;
            for (char ch : query) {
                if (j < pattern.size() && ch == pattern[j]) {
                    j++;
                } else if (isupper((unsigned char)ch)) {
                    // A capital letter the pattern cannot supply at this point rules the query out.
                    ok = false;
                    break;
                }
            }
            answer.push_back(ok && j == pattern.size());
        }
        return answer;
    }
};

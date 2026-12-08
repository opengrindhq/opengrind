#include <string>
#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> findSubstring(string s, vector<string>& words) {
        int k = words[0].size();
        int m = words.size();
        int n = s.size();
        unordered_map<string, int> want;
        for (const string& w : words) want[w]++;
        vector<int> result;
        for (int offset = 0; offset < k; offset++) {
            unordered_map<string, int> seen;
            int left = offset, count = 0;
            for (int right = offset; right + k <= n; right += k) {
                string piece = s.substr(right, k);
                if (want.find(piece) == want.end()) {
                    seen.clear();
                    count = 0;
                    left = right + k;
                    continue;
                }
                seen[piece]++;
                count++;
                while (seen[piece] > want[piece]) {
                    seen[s.substr(left, k)]--;
                    count--;
                    left += k;
                }
                if (count == m) {
                    result.push_back(left);
                    seen[s.substr(left, k)]--;
                    count--;
                    left += k;
                }
            }
        }
        return result;
    }
};

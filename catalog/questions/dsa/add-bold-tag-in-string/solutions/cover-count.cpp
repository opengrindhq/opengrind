#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    string addBoldTag(string s, vector<string>& words) {
        int n = s.size();
        // Each word occurrence adds one to the count where it starts and takes one away just past its end.
        vector<int> change(n + 1, 0);
        for (const string& word : words) {
            int length = word.size();
            for (int start = 0; start + length <= n; start++) {
                if (s.compare(start, length, word) == 0) {
                    change[start]++;
                    change[start + length]--;
                }
            }
        }
        // A character is bold while some occurrence covers it.
        vector<bool> covered(n, false);
        int count = 0;
        for (int i = 0; i < n; i++) {
            count += change[i];
            covered[i] = count > 0;
        }
        string result;
        for (int i = 0; i < n; i++) {
            // A run of covered characters gets one pair of tags, so touching parts merge.
            if (covered[i] && (i == 0 || !covered[i - 1])) result += "<b>";
            result += s[i];
            if (covered[i] && (i == n - 1 || !covered[i + 1])) result += "</b>";
        }
        return result;
    }
};

#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    string addBoldTag(string s, vector<string>& words) {
        int n = s.size();
        // Each match adds one to the change where it starts and takes one away just past its end.
        vector<int> change(n + 1, 0);
        for (const string& word : words) {
            int length = word.size();
            for (int start = 0; start + length <= n; start++) {
                int end = start + length;
                bool matched = s.compare(start, length, word) == 0;
                if (matched) {
                    change[start]++;
                    change[end]--;
                }
            }
        }
        // A character is covered while at least one match is open over it.
        vector<bool> covered(n, false);
        int count = 0;
        for (int i = 0; i < n; i++) {
            count += change[i];
            covered[i] = count > 0;
        }
        string result;
        for (int i = 0; i < n; i++) {
            // Tags go only at the edges of a covered part, so matches that overlap or touch share one pair.
            bool opens = covered[i] && (i == 0 || !covered[i - 1]);
            bool closes = covered[i] && (i == n - 1 || !covered[i + 1]);
            if (opens) result += "<b>";
            result += s[i];
            if (closes) result += "</b>";
        }
        return result;
    }
};

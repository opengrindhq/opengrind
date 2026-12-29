#include <algorithm>
#include <string>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    int longestPalindrome(string s, string t) {
        vector<int> startsInS = palindromesAt(s).first;
        vector<int> endsInT = palindromesAt(t).second;
        int n = s.size(), m = t.size();
        int best = 0;
        // The joined word begins at s[i] and finishes at t[j].
        for (int i = 0; i < n; i++) {
            for (int j = 0; j < m; j++) {
                int left = i, right = j;
                while (left < n && right >= 0 && s[left] == t[right]) {
                    left++;
                    right--;
                }
                int pairs = left - i;
                // What is left for the middle comes from one string alone.
                int fromS = left < n ? startsInS[left] : 0;
                int fromT = right >= 0 ? endsInT[right] : 0;
                int middle = max(fromS, fromT);
                int length = 2 * pairs + middle;
                best = max(best, length);
            }
        }
        return best;
    }

private:
    // The longest palindrome that starts at each letter, and the longest that ends at each letter.
    static pair<vector<int>, vector<int>> palindromesAt(const string& text) {
        int n = text.size();
        vector<int> starting(n, 0), ending(n, 0);
        for (int center = 0; center < 2 * n - 1; center++) {  // each letter, and each gap between two letters
            int left = center / 2;
            int right = left + center % 2;
            while (left >= 0 && right < n && text[left] == text[right]) {
                int length = right - left + 1;
                starting[left] = max(starting[left], length);
                ending[right] = max(ending[right], length);
                left--;
                right++;
            }
        }
        return {starting, ending};
    }
};

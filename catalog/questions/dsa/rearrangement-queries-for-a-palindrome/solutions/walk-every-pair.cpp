#include <array>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<bool> canMakePalindromeQueries(string s, vector<vector<int>>& queries) {
        int n = s.size(), half = n / 2;
        vector<bool> answers;
        for (auto& q : queries) {
            // Position i is paired with position n - 1 - i, so both ranges become runs of pairs.
            int firstLo = q[0], firstHi = q[1] + 1;
            int secondLo = n - 1 - q[3], secondHi = n - q[2];
            // The letters each range holds and has not handed out yet.
            array<int, 26> firstSpare{}, secondSpare{};
            for (int i = q[0]; i <= q[1]; i++) firstSpare[s[i] - 'a']++;
            for (int i = q[2]; i <= q[3]; i++) secondSpare[s[i] - 'a']++;
            bool ok = true;
            for (int i = 0; i < half; i++) {
                char top = s[i], bottom = s[n - 1 - i];
                bool inFirst = firstLo <= i && i < firstHi;
                bool inSecond = secondLo <= i && i < secondHi;
                bool shared = inFirst && inSecond;
                if (shared) continue;  // both letters can change, so nothing is decided here
                if (inFirst) {
                    firstSpare[bottom - 'a']--;  // bottom is fixed, so the first range must match it
                    ok = firstSpare[bottom - 'a'] >= 0;
                } else if (inSecond) {
                    secondSpare[top - 'a']--;
                    ok = secondSpare[top - 'a'] >= 0;
                } else {
                    ok = top == bottom;
                }
                if (!ok) break;
            }
            // What is left goes to the shared pairs, so both sides need the same letters.
            answers.push_back(ok && firstSpare == secondSpare);
        }
        return answers;
    }
};

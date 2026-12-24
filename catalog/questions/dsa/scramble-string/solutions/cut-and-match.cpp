#include <algorithm>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    bool isScramble(string s1, string s2) {
        int n = s1.size();
        // memo[a][b][length]: can the piece of s1 starting at a become the piece of s2 starting at b?
        // 0 is not worked out yet, 1 is yes, 2 is no.
        vector<vector<vector<char>>> memo(n, vector<vector<char>>(n, vector<char>(n + 1, 0)));
        return same(s1, s2, 0, 0, n, memo);
    }

private:
    bool same(const string& s1, const string& s2, int a, int b, int length,
              vector<vector<vector<char>>>& memo) {
        if (memo[a][b][length] != 0) return memo[a][b][length] == 1;
        string piece1 = s1.substr(a, length);
        string piece2 = s2.substr(b, length);
        bool match = piece1 == piece2;
        // Pieces with different letters can never match, so only cut when the letters agree.
        if (!match && sortedLetters(piece1) == sortedLetters(piece2)) {
            bool fits = false;
            for (int cut = 1; cut < length; cut++) {
                int rest = length - cut;
                // Kept in order: s1's first part must sit at the front of s2's piece.
                int first = b, second = b + cut;
                bool firstFits = same(s1, s2, a, first, cut, memo);
                bool secondFits = firstFits && same(s1, s2, a + cut, second, rest, memo);
                fits = firstFits && secondFits;
                if (!fits) {
                    // Swapped: it must sit at the end, behind the other part.
                    first = b + rest;
                    second = b;
                    firstFits = same(s1, s2, a, first, cut, memo);
                    secondFits = firstFits && same(s1, s2, a + cut, second, rest, memo);
                    fits = firstFits && secondFits;
                }
                if (fits) break;
            }
            match = fits;
        }
        memo[a][b][length] = match ? 1 : 2;
        return match;
    }

    string sortedLetters(string piece) {
        sort(piece.begin(), piece.end());
        return piece;
    }
};

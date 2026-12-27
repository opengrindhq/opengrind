#include <string>
#include <unordered_set>
using namespace std;

class Solution {
public:
    int distinctEchoSubstrings(string text) {
        int n = text.size();
        unordered_set<string> seen;
        for (int half = 1; half <= n / 2; half++) {
            for (int start = 0; start + 2 * half <= n; start++) {
                string piece = text.substr(start, half);
                string after = text.substr(start + half, half);
                if (piece == after) {
                    seen.insert(piece + after);
                }
            }
        }
        return (int)seen.size();
    }
};

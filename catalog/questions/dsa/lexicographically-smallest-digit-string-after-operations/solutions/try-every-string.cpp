#include <string>
#include <unordered_set>
#include <vector>
using namespace std;

class Solution {
public:
    string findLexSmallestString(string s, int a, int b) {
        int n = s.size();
        vector<string> found = {s};
        unordered_set<string> seen = {s};
        string best = s;
        size_t front = 0;
        while (front < found.size()) {
            // A copy: adding to found below may move its strings.
            string cur = found[front];
            front++;
            if (cur < best) best = cur;
            string added = cur;
            for (int i = 1; i < n; i += 2) {
                added[i] = char('0' + (cur[i] - '0' + a) % 10);
            }
            string turned = cur.substr(n - b) + cur.substr(0, n - b);
            for (const string& made : {added, turned}) {
                if (seen.insert(made).second) found.push_back(made);
            }
        }
        return best;
    }
};

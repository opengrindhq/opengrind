#include <algorithm>
#include <string>
#include <unordered_map>
#include <unordered_set>
#include <vector>
using namespace std;

class Solution {
public:
    vector<string> shortestSubstrings(vector<string>& arr) {
        int n = arr.size();
        // The distinct substrings of each string, and how many strings contain each one.
        vector<unordered_set<string>> subs(n);
        unordered_map<string, int> owners;
        for (int i = 0; i < n; i++) {
            const string& w = arr[i];
            for (size_t a = 0; a < w.size(); a++) {
                for (size_t b = a + 1; b <= w.size(); b++) {
                    subs[i].insert(w.substr(a, b - a));
                }
            }
            for (const string& sub : subs[i]) owners[sub]++;
        }
        vector<string> answer(n);
        for (int i = 0; i < n; i++) {
            vector<string> cand(subs[i].begin(), subs[i].end());
            // Shortest first, then alphabetical: the first one held by a single string is the answer.
            sort(cand.begin(), cand.end(), [](const string& x, const string& y) {
                return x.size() != y.size() ? x.size() < y.size() : x < y;
            });
            string best;
            for (const string& sub : cand) {
                int count = owners[sub];
                if (count == 1) {
                    best = sub;
                    break;
                }
            }
            answer[i] = best;
        }
        return answer;
    }
};

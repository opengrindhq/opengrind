#include <algorithm>
#include <string>
#include <unordered_set>
#include <vector>
using namespace std;

class Solution {
public:
    int kSimilarity(string s1, string s2) {
        int n = s1.size();
        vector<string> frontier{s1};
        unordered_set<string> seen{s1};
        int steps = 0;
        while (find(frontier.begin(), frontier.end(), s2) == frontier.end()) {
            vector<string> reached;
            for (const string& cur : frontier) {
                string letters = cur;
                // The leftmost wrong position must receive s2[i] from some later wrong position.
                int i = 0;
                while (letters[i] == s2[i]) i++;
                char need = s2[i];
                for (int j = i + 1; j < n; j++) {
                    if (letters[j] == need && letters[j] != s2[j]) {
                        string nxt = letters;
                        swap(nxt[i], nxt[j]);
                        if (seen.insert(nxt).second) reached.push_back(nxt);
                    }
                }
            }
            frontier.swap(reached);
            steps++;
        }
        return steps;
    }
};

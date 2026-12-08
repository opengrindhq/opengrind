#include <algorithm>
#include <string>
#include <unordered_set>
using namespace std;

class Solution {
public:
    int kSimilarity(string s1, string s2) {
        int n = s1.size();
        unordered_set<string> seen{s1};
        unordered_set<string> frontier{s1};
        int steps = 0;
        while (!frontier.count(s2)) {
            unordered_set<string> next;
            for (const string& cur : frontier) {
                string letters = cur;
                int i = 0;
                while (letters[i] == s2[i]) i++;
                for (int j = i + 1; j < n; j++) {
                    if (letters[j] == s2[i] && letters[j] != s2[j]) {
                        swap(letters[i], letters[j]);
                        if (seen.insert(letters).second) next.insert(letters);
                        swap(letters[i], letters[j]);
                    }
                }
            }
            frontier.swap(next);
            steps++;
        }
        return steps;
    }
};

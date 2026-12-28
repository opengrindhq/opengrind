#include <algorithm>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<string> shortestSubstrings(vector<string>& arr) {
        int n = arr.size();
        vector<string> answer;
        for (int i = 0; i < n; i++) {
            const string& w = arr[i];
            int size = w.size();
            // Try each length in turn, checking every substring of w against every other string.
            vector<string> found;
            for (int length = 1; length <= size && found.empty(); length++) {
                for (int start = 0; start + length <= size; start++) {
                    string sub = w.substr(start, length);
                    // The first other string that contains sub, or -1 when none does.
                    int holder = -1;
                    for (int j = 0; j < n && holder < 0; j++) {
                        if (j != i && arr[j].find(sub) != string::npos) holder = j;
                    }
                    if (holder < 0) found.push_back(sub);
                }
            }
            answer.push_back(found.empty() ? "" : *min_element(found.begin(), found.end()));
        }
        return answer;
    }
};

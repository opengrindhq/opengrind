#include <unordered_set>
#include <vector>
using namespace std;

class Solution {
public:
    int countSpecialNodes(vector<int>& encoding) {
        int n = (int)encoding.size() / 2;
        vector<int> values{encoding[0]};
        vector<int> parent{-1};
        int pos = 1;
        for (int node = 0; node < n; node++) {
            int k = encoding[pos++];
            for (int j = 0; j < k; j++) {
                values.push_back(encoding[pos++]);
                parent.push_back(node);
            }
        }
        int count = 0;
        for (int i = 0; i < n; i++) {
            vector<int> path;
            int up = i;
            while (up != -1) {
                path.push_back(up);
                up = parent[up];
            }
            unordered_set<int> different;
            for (int p : path) different.insert(values[p]);
            if (different.size() == path.size()) count++;
        }
        return count;
    }
};

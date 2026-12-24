#include <vector>
using namespace std;

class Solution {
public:
    bool validateBinaryTreeNodes(int n, vector<int>& leftChild, vector<int>& rightChild) {
        for (int root = 0; root < n; root++) {
            vector<bool> seen(n, false);
            vector<int> stack = {root};
            bool repeated = false;
            int reached = 0;
            while (!stack.empty()) {
                int node = stack.back();
                stack.pop_back();
                if (seen[node]) {
                    repeated = true;
                    break;
                }
                seen[node] = true;
                reached++;
                for (int child : {leftChild[node], rightChild[node]}) {
                    if (child != -1) stack.push_back(child);
                }
            }
            if (!repeated && reached == n) return true;
        }
        return false;
    }
};

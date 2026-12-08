#include <vector>
using namespace std;

class Solution {
public:
    bool validateBinaryTreeNodes(int n, vector<int>& leftChild, vector<int>& rightChild) {
        vector<int> parents(n, 0);
        for (int i = 0; i < n; i++) {
            if (leftChild[i] != -1) parents[leftChild[i]]++;
            if (rightChild[i] != -1) parents[rightChild[i]]++;
        }
        int root = -1, roots = 0;
        for (int i = 0; i < n; i++) {
            if (parents[i] > 1) return false;
            if (parents[i] == 0) {
                root = i;
                roots++;
            }
        }
        if (roots != 1) return false;
        vector<int> stack = {root};
        int seen = 0;
        while (!stack.empty()) {
            int node = stack.back();
            stack.pop_back();
            seen++;
            if (leftChild[node] != -1) stack.push_back(leftChild[node]);
            if (rightChild[node] != -1) stack.push_back(rightChild[node]);
        }
        return seen == n;
    }
};

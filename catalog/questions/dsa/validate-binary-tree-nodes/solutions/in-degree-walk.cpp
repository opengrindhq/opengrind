#include <vector>
using namespace std;

class Solution {
public:
    bool validateBinaryTreeNodes(int n, vector<int>& leftChild, vector<int>& rightChild) {
        vector<int> parentCount(n, 0);
        for (int parent = 0; parent < n; parent++) {
            for (int child : {leftChild[parent], rightChild[parent]}) {
                if (child != -1) parentCount[child]++;
            }
        }
        vector<int> roots;
        for (int i = 0; i < n; i++) {
            if (parentCount[i] > 1) return false;
            if (parentCount[i] == 0) roots.push_back(i);
        }
        if (roots.size() != 1) return false;
        int root = roots[0];
        vector<int> stack = {root};
        int reached = 0;
        while (!stack.empty()) {
            int node = stack.back();
            stack.pop_back();
            reached++;
            for (int child : {leftChild[node], rightChild[node]}) {
                if (child != -1) stack.push_back(child);
            }
        }
        return reached == n;
    }
};

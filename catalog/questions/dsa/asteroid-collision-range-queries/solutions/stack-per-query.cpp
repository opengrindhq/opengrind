#include <cstdlib>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> countSurvivors(vector<int>& asteroids, vector<int>& lefts, vector<int>& rights) {
        vector<int> out;
        for (size_t k = 0; k < lefts.size(); k++) {
            int l = lefts[k], r = rights[k];
            vector<int> stack;
            for (int i = l; i <= r; i++) {
                int x = asteroids[i];
                int size = abs(x);
                bool alive = true;
                while (alive && x < 0 && !stack.empty() && stack.back() > 0) {
                    int top = stack.back();
                    if (top < size) {
                        stack.pop_back();
                    } else if (top == size) {
                        stack.pop_back();
                        alive = false;
                    } else {
                        alive = false;
                    }
                }
                if (alive) stack.push_back(x);
            }
            out.push_back((int)stack.size());
        }
        return out;
    }
};

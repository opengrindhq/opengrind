#include <vector>
using namespace std;

class Solution {
public:
    int findJudge(int n, vector<vector<int>>& trust) {
        int needed = n - 1; // everybody except the judge
        for (int person = 1; person <= n; person++) {
            bool trustsSomeone = false;
            for (auto& pair : trust) {
                if (pair[0] == person) {
                    trustsSomeone = true;
                    break;
                }
            }
            if (trustsSomeone) continue;
            int received = 0;
            for (auto& pair : trust) {
                if (pair[1] == person) received++;
            }
            if (received == needed) return person;
        }
        return -1;
    }
};

#include <vector>
using namespace std;

class Solution {
public:
    vector<int> smallerNumbersThanCurrent(vector<int>& nums) {
        vector<int> count(101, 0);
        for (int x : nums) {
            count[x]++;
        }
        // smaller[v] is how many numbers in the list are below v, for each v in the list.
        vector<int> smaller(101, 0);
        int total = 0;
        for (int v = 0; v < 101; v++) {
            if (count[v] > 0) {
                smaller[v] = total;
                total += count[v];
            }
        }
        vector<int> answer;
        for (int x : nums) {
            answer.push_back(smaller[x]);
        }
        return answer;
    }
};

#include <vector>
using namespace std;

class Solution {
public:
    int maximumGroups(vector<int>& grades) {
        long long students = grades.size();
        long long groups = 0;
        long long needed = 1;  // the fewest students that groups + 1 groups can use
        while (needed <= students) {
            groups++;
            needed += groups + 1;
        }
        return (int)groups;
    }
};

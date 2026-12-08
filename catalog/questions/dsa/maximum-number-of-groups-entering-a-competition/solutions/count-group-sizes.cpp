#include <vector>
using namespace std;

class Solution {
public:
    int maximumGroups(vector<int>& grades) {
        long long students = grades.size();
        long long groups = 0;
        // The k-th group needs at least k students, so k groups need k(k+1)/2 students in all.
        while ((groups + 1) * (groups + 2) / 2 <= students) groups++;
        return (int)groups;
    }
};

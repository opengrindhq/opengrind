#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    double average(vector<int>& salary) {
        long long total = 0;
        int lowest = salary[0];
        int highest = salary[0];
        for (int value : salary) {
            total += value;
            lowest = min(lowest, value);
            highest = max(highest, value);
        }
        long long rest = total - lowest - highest;
        int count = salary.size() - 2;  // how many salaries are left
        double answer = static_cast<double>(rest) / count;
        return answer;
    }
};

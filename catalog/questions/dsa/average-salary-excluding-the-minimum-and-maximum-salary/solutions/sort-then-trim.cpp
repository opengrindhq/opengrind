#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    double average(vector<int>& salary) {
        vector<int> ordered = salary;  // a sorted copy: the lowest is first, the highest is last
        sort(ordered.begin(), ordered.end());
        vector<int> middle(ordered.begin() + 1, ordered.end() - 1);
        long long rest = 0;
        for (int value : middle) {
            rest += value;
        }
        int count = middle.size();
        double answer = static_cast<double>(rest) / count;
        return answer;
    }
};

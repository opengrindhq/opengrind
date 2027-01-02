#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    long long findTheArrayConcVal(vector<int>& nums) {
        vector<int> rest = nums;
        long long total = 0;
        while (!rest.empty()) {
            string back = "";
            if (rest.size() > 1) {
                back = to_string(rest.back());
                rest.pop_back();
            }
            string front = to_string(rest.front());
            rest.erase(rest.begin());  // every number behind it shifts one place
            string joined = front + back;
            total += stoll(joined);
        }
        return total;
    }
};

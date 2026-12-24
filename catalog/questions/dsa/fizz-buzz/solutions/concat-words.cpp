#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<string> fizzBuzz(int n) {
        vector<string> answer;
        for (int i = 1; i <= n; i++) {
            int rest3 = i % 3;
            int rest5 = i % 5;
            string label = "";
            if (rest3 == 0) {
                label += "Fizz";
            }
            if (rest5 == 0) {
                label += "Buzz";
            }
            answer.push_back(label.empty() ? to_string(i) : label);
        }
        return answer;
    }
};

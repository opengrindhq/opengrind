#include <string>
using namespace std;

class Solution {
public:
    string smallestParenthesizedSum(string expression) {
        size_t plus = expression.find('+');
        string left = expression.substr(0, plus);
        string right = expression.substr(plus + 1);
        long long bestValue = -1;
        string bestText;
        for (size_t i = 0; i < left.size(); i++) {
            for (size_t j = 1; j <= right.size(); j++) {
                long long outerLeft = i > 0 ? stoll(left.substr(0, i)) : 1;
                long long inner = stoll(left.substr(i)) + stoll(right.substr(0, j));
                long long outerRight = j < right.size() ? stoll(right.substr(j)) : 1;
                long long value = outerLeft * inner * outerRight;
                string placed = left.substr(0, i) + "(" + left.substr(i) + "+" + right.substr(0, j) + ")" + right.substr(j);
                if (bestValue < 0 || value < bestValue) {
                    bestValue = value;
                    bestText = placed;
                }
            }
        }
        return bestText;
    }
};

#include <string>
#include <utility>
using namespace std;

class Solution {
public:
    string complexNumberMultiply(string num1, string num2) {
        auto [a, b] = parts(num1);
        auto [c, d] = parts(num2);
        int ac = a * c;
        int ad = a * d;
        int bc = b * c;
        int bd = b * d;  // carries i * i, which is -1
        int realSum = ac - bd;
        int imagSum = ad + bc;
        return to_string(realSum) + "+" + to_string(imagSum) + "i";
    }

private:
    pair<int, int> parts(const string& text) {
        size_t plus = text.find('+');
        string realText = text.substr(0, plus);
        int real = stoi(realText);
        string imagText = text.substr(plus + 1, text.size() - plus - 2);
        int imag = stoi(imagText);
        return {real, imag};
    }
};

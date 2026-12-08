#include <string>
#include <utility>
using namespace std;

class Solution {
public:
    string complexNumberMultiply(string num1, string num2) {
        auto [a, b] = parse(num1);
        auto [c, d] = parse(num2);
        return to_string(a * c - b * d) + "+" + to_string(a * d + b * c) + "i";
    }

private:
    pair<int, int> parse(const string& text) {
        size_t plus = text.find('+');
        int real = stoi(text.substr(0, plus));
        int imag = stoi(text.substr(plus + 1, text.size() - plus - 2));
        return {real, imag};
    }
};

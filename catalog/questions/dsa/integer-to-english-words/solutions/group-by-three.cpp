#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    string numberToWords(int num) {
        if (num == 0) return "Zero";
        const vector<int> values = {1000000000, 1000000, 1000};
        const vector<string> scales = {"Billion", "Million", "Thousand"};
        vector<string> parts;
        int rest = num;
        for (size_t i = 0; i < scales.size(); i++) {
            int block = rest / values[i];
            rest %= values[i];
            if (block > 0) {
                string spelled = belowThousand(block);
                string said = spelled + " " + scales[i];
                parts.push_back(said);
            }
        }
        int block = rest;
        if (block > 0) {
            string last = belowThousand(block); // no scale word
            parts.push_back(last);
        }
        return joined(parts);
    }

private:
    string belowThousand(int n) {
        static const vector<string> ONES = {"", "One", "Two", "Three", "Four", "Five", "Six", "Seven", "Eight", "Nine"};
        static const vector<string> TEENS = {"Ten", "Eleven", "Twelve", "Thirteen", "Fourteen", "Fifteen",
                                             "Sixteen", "Seventeen", "Eighteen", "Nineteen"};
        static const vector<string> TENS = {"", "", "Twenty", "Thirty", "Forty", "Fifty", "Sixty", "Seventy", "Eighty", "Ninety"};
        int hundreds = n / 100;
        int tail = n % 100;
        int tens = tail / 10;
        int ones = tail % 10;
        vector<string> words;
        if (hundreds > 0) {
            words.push_back(ONES[hundreds]);
            words.push_back("Hundred");
        }
        if (tail >= 20) {
            words.push_back(TENS[tens]);
            if (ones > 0) words.push_back(ONES[ones]);
        } else if (tail >= 10) {
            words.push_back(TEENS[ones]);
        } else if (tail > 0) {
            words.push_back(ONES[ones]);
        }
        string text = joined(words);
        return text;
    }

    string joined(const vector<string>& words) {
        string line;
        for (const string& word : words) {
            if (!line.empty()) line += " ";
            line += word;
        }
        return line;
    }
};

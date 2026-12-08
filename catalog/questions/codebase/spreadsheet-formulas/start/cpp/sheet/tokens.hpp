// Splits the text of a formula (without its leading =) into tokens.
#pragma once

#include <stdexcept>
#include <string>
#include <vector>

struct Token {
    enum class Kind { Number, Name, Range, Operator, Open, Close, Comma };
    Kind kind;
    std::string text;  // Number: 12, 3.5. Name: B7 or a function's name. Range: A1:B3.
};

// Text that can't be split into tokens.
struct TokenError : std::runtime_error {
    using std::runtime_error::runtime_error;
};

namespace tokens {

inline bool isDigit(char ch) { return ch >= '0' && ch <= '9'; }
inline bool isLetter(char ch) { return (ch >= 'A' && ch <= 'Z') || (ch >= 'a' && ch <= 'z'); }
inline bool isSpace(char ch) { return ch == ' ' || (ch >= '\t' && ch <= '\r'); }

inline bool startsNumber(const std::string& text, std::size_t i) {
    char ch = text[i];
    if (isDigit(ch) || ch == '.') return true;
    return ch == '-' && i + 1 < text.size() && isDigit(text[i + 1]);
}

inline std::size_t wordEnd(const std::string& text, std::size_t i) {
    while (i < text.size() && (isLetter(text[i]) || isDigit(text[i]))) i++;
    return i;
}

inline std::string upper(std::string word) {
    for (char& ch : word) {
        if (ch >= 'a' && ch <= 'z') ch = static_cast<char>(ch - 'a' + 'A');
    }
    return word;
}

inline std::vector<Token> tokenize(const std::string& text) {
    std::vector<Token> out;
    std::size_t i = 0;
    while (i < text.size()) {
        char ch = text[i];
        if (isSpace(ch)) {
            i++;
        } else if (startsNumber(text, i)) {
            std::size_t end = i + 1;
            while (end < text.size() && (isDigit(text[end]) || text[end] == '.')) end++;
            out.push_back({Token::Kind::Number, text.substr(i, end - i)});
            i = end;
        } else if (isLetter(ch)) {
            std::size_t end = wordEnd(text, i);
            std::string word = upper(text.substr(i, end - i));
            if (end < text.size() && text[end] == ':') {
                std::size_t secondEnd = wordEnd(text, end + 1);
                out.push_back({Token::Kind::Range, word + ":" + upper(text.substr(end + 1, secondEnd - end - 1))});
                end = secondEnd;
            } else {
                out.push_back({Token::Kind::Name, word});
            }
            i = end;
        } else if (ch == '+' || ch == '-' || ch == '*' || ch == '/') {
            out.push_back({Token::Kind::Operator, std::string(1, ch)});
            i++;
        } else if (ch == '(') {
            out.push_back({Token::Kind::Open, "("});
            i++;
        } else if (ch == ')') {
            out.push_back({Token::Kind::Close, ")"});
            i++;
        } else if (ch == ',') {
            out.push_back({Token::Kind::Comma, ","});
            i++;
        } else {
            throw TokenError(std::string("unexpected '") + ch + "' at " + std::to_string(i));
        }
    }
    return out;
}

}  // namespace tokens

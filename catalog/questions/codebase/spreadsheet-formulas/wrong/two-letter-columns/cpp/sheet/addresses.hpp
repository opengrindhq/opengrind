// Cell addresses like B7: letters for the column, then the row. Columns and rows count from 1.
#pragma once

#include <algorithm>
#include <optional>
#include <string>
#include <vector>

// A cell's place in the sheet.
struct Address {
    int column;
    int row;
};

namespace addresses {

constexpr int MAX_COLUMN = 18278;  // ZZZ
constexpr int MAX_ROW = 1'000'000;

// A is 1, Z is 26, AA is 27.
inline int columnNumber(const std::string& letters) {
    if (letters.size() == 2) return (letters[0] - 'A' + 1) * 26 + (letters[1] - 'A' + 1);
    int number = 0;
    for (char letter : letters) number = number * 26 + (letter - 'A');
    return number + 1;
}

inline std::string columnLetters(int number) {
    std::string letters;
    while (number > 0) {
        letters.insert(letters.begin(), static_cast<char>('A' + (number - 1) % 26));
        number = (number - 1) / 26;
    }
    return letters;
}

// The address of a cell inside the sheet, if the name is one: one to three capital letters, then a row.
inline std::optional<Address> parse(const std::string& name) {
    std::size_t split = 0;
    while (split < name.size() && name[split] >= 'A' && name[split] <= 'Z') split++;
    std::size_t digits = name.size() - split;
    if (split < 1 || split > 3 || digits < 1 || digits > 7 || name[split] == '0') return std::nullopt;
    for (std::size_t i = split; i < name.size(); i++) {
        if (name[i] < '0' || name[i] > '9') return std::nullopt;
    }
    int column = columnNumber(name.substr(0, split));
    int row = std::stoi(name.substr(split));
    if (column > MAX_COLUMN || row > MAX_ROW) return std::nullopt;
    return Address{column, row};
}

inline std::string name(int column, int row) {
    return columnLetters(column) + std::to_string(row);
}

// The names of every cell in the block with these two corners, column by column.
// The corners may come in any order: B3:A1 is the same block as A1:B3.
inline std::vector<std::string> cellsBetween(const Address& first, const Address& last) {
    int left = std::min(first.column, last.column), right = std::max(first.column, last.column);
    int top = std::min(first.row, last.row), bottom = std::max(first.row, last.row);
    int width = right - left + 1;
    std::vector<std::string> names;
    for (int column = left; column < left + width; column++) {
        for (int row = top; row <= bottom; row++) names.push_back(name(column, row));
    }
    return names;
}

}  // namespace addresses

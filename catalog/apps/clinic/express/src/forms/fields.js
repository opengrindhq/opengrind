// The checks for request bodies, written by hand. A field takes the value the JSON body had (undefined when it was
// left out) and returns the cleaned value, or throws a FieldError in the API's own wording. A form is a list of
// fields; see forms/index.js.
const { parseClockTime, parseDate, parseLocalDateTime } = require('../util/dates');
const money = require('../util/money');

class FieldError extends Error {
  /** `nested` marks a message that already starts with the place inside the field, such as `[0].quantity: ...`. */
  constructor(message, { nested = false } = {}) {
    super(message);
    this.name = 'FieldError';
    this.nested = nested;
  }
}

const MESSAGES = Object.freeze({
  required: 'must not be null',
  invalid: 'cannot read this value',
  amountBounds: 'numeric value out of bounds (<8 digits>.<2 digits> expected)',
});

const EMAIL = /^[^\s@]+@[^\s@]+\.[^\s@]+$/;

function isBlank(value) {
  return value == null || (typeof value === 'string' && value.trim() === '');
}

/** Text as sent; the services trim it. `blankOk: false` refuses missing text and text that is only spaces. */
function text({ blankOk = true, minLength = 0, maxLength = null, pattern = null, patternMessage = null,
  email = false } = {}) {
  return (value) => {
    if (isBlank(value)) {
      if (!blankOk) throw new FieldError('must not be blank');
      if (value == null) return null;
    }
    if (typeof value !== 'string') throw new FieldError(MESSAGES.invalid);
    if (maxLength !== null && (value.length < minLength || value.length > maxLength)) {
      throw new FieldError(`size must be between ${minLength} and ${maxLength}`);
    }
    if (email && value.trim() && !EMAIL.test(value)) throw new FieldError('must be a well-formed email address');
    if (pattern !== null && value && !new RegExp(`^(?:${pattern.source})$`).test(value)) {
      throw new FieldError(patternMessage);
    }
    return value;
  };
}

/** A whole number. With `fallback`, a missing value is that number; without one, it is required unless `optional`. */
function wholeNumber({ fallback = null, optional = false, min = null, max = null } = {}) {
  return (value) => {
    let number;
    if (value == null || value === '') {
      if (fallback !== null) number = fallback;
      else if (optional) return null;
      else throw new FieldError(MESSAGES.required);
    } else if (typeof value === 'number' && Number.isInteger(value)) number = value;
    else if (typeof value === 'string' && /^\s*[+-]?\d+\s*$/.test(value)) number = Number(value);
    else throw new FieldError(MESSAGES.invalid);
    if (min !== null && number < min) throw new FieldError(`must be greater than or equal to ${min}`);
    if (max !== null && number > max) throw new FieldError(`must be less than or equal to ${max}`);
    return number;
  };
}

/**
 * An amount of money: a JSON number or a string, at most two decimals. It stays as sent; util/money.js's of() makes
 * cents of it. `min` is written as the API writes amounts.
 */
function amount({ min = null } = {}) {
  return (value) => {
    if (value == null || value === '') throw new FieldError(MESSAGES.required);
    if (typeof value !== 'number' && typeof value !== 'string') throw new FieldError(MESSAGES.invalid);
    const parts = money.decimalParts(value);
    if (!parts) throw new FieldError(MESSAGES.invalid);
    const whole = parts.whole.replace(/^0+(?=\d)/, '');
    if (parts.fraction.replace(/0+$/, '').length > 2 || whole.length > 8) throw new FieldError(MESSAGES.amountBounds);
    if (min !== null && money.of(value) < money.of(min)) throw new FieldError(`must be greater than or equal to ${min}`);
    return value;
  };
}

/** A local date and time with no zone, such as `2027-03-16T10:30:00`. */
function localDateTime() {
  return (value) => {
    if (value == null || value === '') throw new FieldError(MESSAGES.required);
    const parsed = parseLocalDateTime(value);
    if (!parsed) throw new FieldError(MESSAGES.invalid);
    return parsed;
  };
}

/** A date, `2027-03-16`. */
function date({ optional = false } = {}) {
  return (value) => {
    if (value == null || value === '') {
      if (optional) return null;
      throw new FieldError(MESSAGES.required);
    }
    const parsed = parseDate(value);
    if (!parsed) throw new FieldError(MESSAGES.invalid);
    return parsed;
  };
}

/** A time of day, `09:00`, as minutes after midnight. */
function clockTime() {
  return (value) => {
    if (value == null || value === '') throw new FieldError(MESSAGES.required);
    const parsed = parseClockTime(value);
    if (parsed === null) throw new FieldError(MESSAGES.invalid);
    return parsed;
  };
}

/** One of a fixed list of names. */
function choice(names) {
  return (value) => {
    if (value == null || value === '') throw new FieldError(MESSAGES.required);
    if (!names.includes(value)) throw new FieldError(MESSAGES.invalid);
    return value;
  };
}

/** true or false; missing means false. */
function flag() {
  return (value) => {
    if (value == null || value === '') return false;
    if (typeof value !== 'boolean') throw new FieldError(MESSAGES.invalid);
    return value;
  };
}

/**
 * A JSON list of `minItems` to `maxItems` items. With `item`, a form, each item is checked by it and becomes its
 * cleaned value; without one, the items are kept as they came.
 */
function list({ minItems = 0, maxItems = null, item = null, optional = false } = {}) {
  return (value) => {
    if (value == null) {
      if (optional) return null;
      throw new FieldError(MESSAGES.required);
    }
    if (!Array.isArray(value)) throw new FieldError(MESSAGES.invalid);
    if (minItems && value.length === 0) throw new FieldError('must not be empty');
    if (maxItems !== null && value.length > maxItems) {
      throw new FieldError(`size must be between ${minItems} and ${maxItems}`);
    }
    if (item === null) return value;
    return value.map((entry, index) => {
      if (entry === null || typeof entry !== 'object' || Array.isArray(entry)) {
        throw new FieldError(`[${index}]: ${MESSAGES.invalid}`, { nested: true });
      }
      try {
        return item.clean(entry);
      } catch (error) {
        if (!(error instanceof FormError)) throw error;
        throw new FieldError(`[${index}].${error.field}: ${error.message}`, { nested: true });
      }
    });
  };
}

/** A form's first failed field: its name and what is wrong. */
class FormError extends Error {
  constructor(field, message, nested) {
    super(message);
    this.name = 'FormError';
    this.field = field;
    this.nested = nested;
  }

  /** The API's message: `lines[0].quantity: must be greater than or equal to 1`. */
  describe() {
    if (this.field === null) return this.message;
    return this.nested ? `${this.field}${this.message}` : `${this.field}: ${this.message}`;
  }
}

/**
 * A form: named fields, checked in order, then `check(cleaned)` for rules across fields, which throws a FieldError
 * naming its field with `field`. Fields the body has and the form doesn't are ignored.
 */
function form(fields, { check = null } = {}) {
  return {
    fields,
    clean(data) {
      const cleaned = {};
      for (const [name, field] of Object.entries(fields)) {
        try {
          cleaned[name] = field(data[name]);
        } catch (error) {
          if (!(error instanceof FieldError)) throw error;
          throw new FormError(name, error.message, error.nested);
        }
      }
      if (check) {
        try {
          check(cleaned);
        } catch (error) {
          if (!(error instanceof FieldError)) throw error;
          throw new FormError(error.field ?? null, error.message, false);
        }
      }
      return cleaned;
    },
  };
}

module.exports = {
  FieldError, FormError, MESSAGES, text, wholeNumber, amount, localDateTime, date, clockTime, choice, flag, list, form,
};

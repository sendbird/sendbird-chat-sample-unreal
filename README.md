
# Sendbird Chat Sample for Unreal

[![Platform](https://img.shields.io/badge/platform-unreal-black.svg)](https://github.com/sendbird/sendbird-chat-sample-unreal)
[![Languages](https://img.shields.io/badge/language-c++-black.svg)](https://github.com/sendbird/sendbird-chat-sample-unreal)

## Introduction

[Sendbird](https://sendbird.com) provides the chat API and SDK for your app, enabling real-time communication among the users.

- [**Chat Sample**](#chat-sample) has core chat features. Group channel and open channel are the two main channel types in which you can create various subtypes where users can send and receive messages. This sample is written with [Sendbird Chat SDK for Unreal](https://github.com/sendbird/sendbird-chat-sdk-unreal).

<br />

## Requirements

- `UE_4.27`

## Supported Platforms

- `Android`, `iOS`, `Windows`, `Mac`

## Run the Sample

1. [Install **Unreal Engine** `4.27.x`](https://www.unrealengine.com/download).
2.  **Clone** the project from this repository.
    - `git clone git@github.com:sendbird/sendbird-chat-sample-unreal.git`
3. Use **Unreal Engine** to run `SendbirdSample.uproject` in sample root folder.
4. To replace Application ID with your own application ID, follow these steps. ([https://dashboard.sendbird.com](https://dashboard.sendbird.com))
    - Copy your application id from the [Sendbird Dashboard](https://dashboard.sendbird.com/).
    
    - In **Unreal Engine**, click `Open Level Blueprint`.

        ![Open Level Blueprint](https://i.imgur.com/drlv55C.png)

    - Replace Application ID with your Application ID.

        ![App Id](https://i.imgur.com/uvjLBNX.png)

5. [Allow the sample to connect](#allow-the-sample-to-connect) to your application.

6. Press the **Play** button to run the sample and test the features.

## Allow the sample to connect
For security, new Sendbird applications turn off two things by default: logging in without an access token, and retrieving the user list. The `UE_4.27` sample needs only the first, and the `UE_5.2` sample needs both. Turn on what you need only in a **test application**.

In the [Sendbird Dashboard](https://dashboard.sendbird.com), select your application, go to **Settings > Application > Security**, and change:

1. **Access token permission**: select **Read & Write**, so the sample can log in with only a user ID.
2. **Access control list**: turn on **Allow retrieving user list**, so the `UE_5.2` sample can show a list of users.

Select **Save** in each section.

Or use the [Sendbird CLI](https://tools.docs.sendbird.com/readme/quickstart) 0.7.0 or later, which requires Node.js 22.23.4+ (22.x) or 24.22.1+ (24.x). In `sendbird setup`, select your **test application** and save it as the default, because the next commands change that application.

```bash
npm install -g @sendbird/cli@latest
sendbird setup
sendbird app auth-policy set --guest-user-policy 0 --yes
# UE_5.2 only
sendbird app sdk-acl set --allow-user-list-from-sdk true --yes
```

To turn them off again, run the `sendbird app` commands with `--guest-user-policy 2` and `--allow-user-list-from-sdk false`.

A user who has been issued a token always needs it, so log in with a user ID that has none.

> **Warning**: With these settings, anyone who has your application ID can log in as any user who has no token, and can list your users. Don't use them in production. Select **Deny login**, turn off **Allow retrieving user list**, and authenticate users with a token.
